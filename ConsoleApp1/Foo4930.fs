namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4930 =
    | Foo of Foo4929
    | Bar

[<RequireQualifiedAccess>]
module Foo4930 =
    let foo: Foo4930 = Foo4930.Foo Foo4929.foo

    let tryGetFoo (foo: Foo4930) : Foo4929 option =
        match foo with
        | Foo4930.Foo foo -> Some foo
        | Foo4930.Bar -> None
