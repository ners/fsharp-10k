namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4650 =
    | Foo of Foo4649
    | Bar

[<RequireQualifiedAccess>]
module Foo4650 =
    let foo: Foo4650 = Foo4650.Foo Foo4649.foo

    let tryGetFoo (foo: Foo4650) : Foo4649 option =
        match foo with
        | Foo4650.Foo foo -> Some foo
        | Foo4650.Bar -> None
