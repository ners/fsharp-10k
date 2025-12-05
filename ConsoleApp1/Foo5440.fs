namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5440 =
    | Foo of Foo5439
    | Bar

[<RequireQualifiedAccess>]
module Foo5440 =
    let foo: Foo5440 = Foo5440.Foo Foo5439.foo

    let tryGetFoo (foo: Foo5440) : Foo5439 option =
        match foo with
        | Foo5440.Foo foo -> Some foo
        | Foo5440.Bar -> None
