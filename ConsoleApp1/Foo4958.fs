namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4958 =
    | Foo of Foo4957
    | Bar

[<RequireQualifiedAccess>]
module Foo4958 =
    let foo: Foo4958 = Foo4958.Foo Foo4957.foo

    let tryGetFoo (foo: Foo4958) : Foo4957 option =
        match foo with
        | Foo4958.Foo foo -> Some foo
        | Foo4958.Bar -> None
