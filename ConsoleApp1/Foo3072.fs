namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3072 =
    | Foo of Foo3071
    | Bar

[<RequireQualifiedAccess>]
module Foo3072 =
    let foo: Foo3072 = Foo3072.Foo Foo3071.foo

    let tryGetFoo (foo: Foo3072) : Foo3071 option =
        match foo with
        | Foo3072.Foo foo -> Some foo
        | Foo3072.Bar -> None
