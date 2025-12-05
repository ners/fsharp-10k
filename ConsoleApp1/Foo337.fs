namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo337 =
    | Foo of Foo336
    | Bar

[<RequireQualifiedAccess>]
module Foo337 =
    let foo: Foo337 = Foo337.Foo Foo336.foo

    let tryGetFoo (foo: Foo337) : Foo336 option =
        match foo with
        | Foo337.Foo foo -> Some foo
        | Foo337.Bar -> None
