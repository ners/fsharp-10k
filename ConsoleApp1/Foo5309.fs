namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5309 =
    | Foo of Foo5308
    | Bar

[<RequireQualifiedAccess>]
module Foo5309 =
    let foo: Foo5309 = Foo5309.Foo Foo5308.foo

    let tryGetFoo (foo: Foo5309) : Foo5308 option =
        match foo with
        | Foo5309.Foo foo -> Some foo
        | Foo5309.Bar -> None
