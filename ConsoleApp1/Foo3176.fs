namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3176 =
    | Foo of Foo3175
    | Bar

[<RequireQualifiedAccess>]
module Foo3176 =
    let foo: Foo3176 = Foo3176.Foo Foo3175.foo

    let tryGetFoo (foo: Foo3176) : Foo3175 option =
        match foo with
        | Foo3176.Foo foo -> Some foo
        | Foo3176.Bar -> None
