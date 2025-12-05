namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4888 =
    | Foo of Foo4887
    | Bar

[<RequireQualifiedAccess>]
module Foo4888 =
    let foo: Foo4888 = Foo4888.Foo Foo4887.foo

    let tryGetFoo (foo: Foo4888) : Foo4887 option =
        match foo with
        | Foo4888.Foo foo -> Some foo
        | Foo4888.Bar -> None
