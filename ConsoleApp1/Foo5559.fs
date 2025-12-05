namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5559 =
    | Foo of Foo5558
    | Bar

[<RequireQualifiedAccess>]
module Foo5559 =
    let foo: Foo5559 = Foo5559.Foo Foo5558.foo

    let tryGetFoo (foo: Foo5559) : Foo5558 option =
        match foo with
        | Foo5559.Foo foo -> Some foo
        | Foo5559.Bar -> None
