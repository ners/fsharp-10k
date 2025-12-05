namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5945 =
    | Foo of Foo5944
    | Bar

[<RequireQualifiedAccess>]
module Foo5945 =
    let foo: Foo5945 = Foo5945.Foo Foo5944.foo

    let tryGetFoo (foo: Foo5945) : Foo5944 option =
        match foo with
        | Foo5945.Foo foo -> Some foo
        | Foo5945.Bar -> None
