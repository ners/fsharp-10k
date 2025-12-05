namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4824 =
    | Foo of Foo4823
    | Bar

[<RequireQualifiedAccess>]
module Foo4824 =
    let foo: Foo4824 = Foo4824.Foo Foo4823.foo

    let tryGetFoo (foo: Foo4824) : Foo4823 option =
        match foo with
        | Foo4824.Foo foo -> Some foo
        | Foo4824.Bar -> None
