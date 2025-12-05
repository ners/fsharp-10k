namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5436 =
    | Foo of Foo5435
    | Bar

[<RequireQualifiedAccess>]
module Foo5436 =
    let foo: Foo5436 = Foo5436.Foo Foo5435.foo

    let tryGetFoo (foo: Foo5436) : Foo5435 option =
        match foo with
        | Foo5436.Foo foo -> Some foo
        | Foo5436.Bar -> None
