namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5035 =
    | Foo of Foo5034
    | Bar

[<RequireQualifiedAccess>]
module Foo5035 =
    let foo: Foo5035 = Foo5035.Foo Foo5034.foo

    let tryGetFoo (foo: Foo5035) : Foo5034 option =
        match foo with
        | Foo5035.Foo foo -> Some foo
        | Foo5035.Bar -> None
