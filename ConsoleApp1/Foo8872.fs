namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8872 =
    | Foo of Foo8871
    | Bar

[<RequireQualifiedAccess>]
module Foo8872 =
    let foo: Foo8872 = Foo8872.Foo Foo8871.foo

    let tryGetFoo (foo: Foo8872) : Foo8871 option =
        match foo with
        | Foo8872.Foo foo -> Some foo
        | Foo8872.Bar -> None
