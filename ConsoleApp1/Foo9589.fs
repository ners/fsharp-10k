namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9589 =
    | Foo of Foo9588
    | Bar

[<RequireQualifiedAccess>]
module Foo9589 =
    let foo: Foo9589 = Foo9589.Foo Foo9588.foo

    let tryGetFoo (foo: Foo9589) : Foo9588 option =
        match foo with
        | Foo9589.Foo foo -> Some foo
        | Foo9589.Bar -> None
