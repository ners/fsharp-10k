namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4174 =
    | Foo of Foo4173
    | Bar

[<RequireQualifiedAccess>]
module Foo4174 =
    let foo: Foo4174 = Foo4174.Foo Foo4173.foo

    let tryGetFoo (foo: Foo4174) : Foo4173 option =
        match foo with
        | Foo4174.Foo foo -> Some foo
        | Foo4174.Bar -> None
