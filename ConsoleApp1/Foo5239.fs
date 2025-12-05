namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5239 =
    | Foo of Foo5238
    | Bar

[<RequireQualifiedAccess>]
module Foo5239 =
    let foo: Foo5239 = Foo5239.Foo Foo5238.foo

    let tryGetFoo (foo: Foo5239) : Foo5238 option =
        match foo with
        | Foo5239.Foo foo -> Some foo
        | Foo5239.Bar -> None
