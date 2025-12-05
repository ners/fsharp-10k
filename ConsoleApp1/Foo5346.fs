namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5346 =
    | Foo of Foo5345
    | Bar

[<RequireQualifiedAccess>]
module Foo5346 =
    let foo: Foo5346 = Foo5346.Foo Foo5345.foo

    let tryGetFoo (foo: Foo5346) : Foo5345 option =
        match foo with
        | Foo5346.Foo foo -> Some foo
        | Foo5346.Bar -> None
