namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8073 =
    | Foo of Foo8072
    | Bar

[<RequireQualifiedAccess>]
module Foo8073 =
    let foo: Foo8073 = Foo8073.Foo Foo8072.foo

    let tryGetFoo (foo: Foo8073) : Foo8072 option =
        match foo with
        | Foo8073.Foo foo -> Some foo
        | Foo8073.Bar -> None
