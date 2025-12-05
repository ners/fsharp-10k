namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5750 =
    | Foo of Foo5749
    | Bar

[<RequireQualifiedAccess>]
module Foo5750 =
    let foo: Foo5750 = Foo5750.Foo Foo5749.foo

    let tryGetFoo (foo: Foo5750) : Foo5749 option =
        match foo with
        | Foo5750.Foo foo -> Some foo
        | Foo5750.Bar -> None
