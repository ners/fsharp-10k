namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo159 =
    | Foo of Foo158
    | Bar

[<RequireQualifiedAccess>]
module Foo159 =
    let foo: Foo159 = Foo159.Foo Foo158.foo

    let tryGetFoo (foo: Foo159) : Foo158 option =
        match foo with
        | Foo159.Foo foo -> Some foo
        | Foo159.Bar -> None
