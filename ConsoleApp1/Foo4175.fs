namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4175 =
    | Foo of Foo4174
    | Bar

[<RequireQualifiedAccess>]
module Foo4175 =
    let foo: Foo4175 = Foo4175.Foo Foo4174.foo

    let tryGetFoo (foo: Foo4175) : Foo4174 option =
        match foo with
        | Foo4175.Foo foo -> Some foo
        | Foo4175.Bar -> None
