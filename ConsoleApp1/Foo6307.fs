namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6307 =
    | Foo of Foo6306
    | Bar

[<RequireQualifiedAccess>]
module Foo6307 =
    let foo: Foo6307 = Foo6307.Foo Foo6306.foo

    let tryGetFoo (foo: Foo6307) : Foo6306 option =
        match foo with
        | Foo6307.Foo foo -> Some foo
        | Foo6307.Bar -> None
