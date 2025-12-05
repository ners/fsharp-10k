namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5601 =
    | Foo of Foo5600
    | Bar

[<RequireQualifiedAccess>]
module Foo5601 =
    let foo: Foo5601 = Foo5601.Foo Foo5600.foo

    let tryGetFoo (foo: Foo5601) : Foo5600 option =
        match foo with
        | Foo5601.Foo foo -> Some foo
        | Foo5601.Bar -> None
