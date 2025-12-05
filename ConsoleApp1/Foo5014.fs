namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5014 =
    | Foo of Foo5013
    | Bar

[<RequireQualifiedAccess>]
module Foo5014 =
    let foo: Foo5014 = Foo5014.Foo Foo5013.foo

    let tryGetFoo (foo: Foo5014) : Foo5013 option =
        match foo with
        | Foo5014.Foo foo -> Some foo
        | Foo5014.Bar -> None
