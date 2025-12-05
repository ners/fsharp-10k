namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5608 =
    | Foo of Foo5607
    | Bar

[<RequireQualifiedAccess>]
module Foo5608 =
    let foo: Foo5608 = Foo5608.Foo Foo5607.foo

    let tryGetFoo (foo: Foo5608) : Foo5607 option =
        match foo with
        | Foo5608.Foo foo -> Some foo
        | Foo5608.Bar -> None
