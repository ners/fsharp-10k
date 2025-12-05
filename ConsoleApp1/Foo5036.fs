namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5036 =
    | Foo of Foo5035
    | Bar

[<RequireQualifiedAccess>]
module Foo5036 =
    let foo: Foo5036 = Foo5036.Foo Foo5035.foo

    let tryGetFoo (foo: Foo5036) : Foo5035 option =
        match foo with
        | Foo5036.Foo foo -> Some foo
        | Foo5036.Bar -> None
