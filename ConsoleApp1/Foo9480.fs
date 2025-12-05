namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9480 =
    | Foo of Foo9479
    | Bar

[<RequireQualifiedAccess>]
module Foo9480 =
    let foo: Foo9480 = Foo9480.Foo Foo9479.foo

    let tryGetFoo (foo: Foo9480) : Foo9479 option =
        match foo with
        | Foo9480.Foo foo -> Some foo
        | Foo9480.Bar -> None
