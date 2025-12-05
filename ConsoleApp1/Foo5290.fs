namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5290 =
    | Foo of Foo5289
    | Bar

[<RequireQualifiedAccess>]
module Foo5290 =
    let foo: Foo5290 = Foo5290.Foo Foo5289.foo

    let tryGetFoo (foo: Foo5290) : Foo5289 option =
        match foo with
        | Foo5290.Foo foo -> Some foo
        | Foo5290.Bar -> None
