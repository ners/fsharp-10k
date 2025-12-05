namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5560 =
    | Foo of Foo5559
    | Bar

[<RequireQualifiedAccess>]
module Foo5560 =
    let foo: Foo5560 = Foo5560.Foo Foo5559.foo

    let tryGetFoo (foo: Foo5560) : Foo5559 option =
        match foo with
        | Foo5560.Foo foo -> Some foo
        | Foo5560.Bar -> None
