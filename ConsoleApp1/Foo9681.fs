namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9681 =
    | Foo of Foo9680
    | Bar

[<RequireQualifiedAccess>]
module Foo9681 =
    let foo: Foo9681 = Foo9681.Foo Foo9680.foo

    let tryGetFoo (foo: Foo9681) : Foo9680 option =
        match foo with
        | Foo9681.Foo foo -> Some foo
        | Foo9681.Bar -> None
