namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4587 =
    | Foo of Foo4586
    | Bar

[<RequireQualifiedAccess>]
module Foo4587 =
    let foo: Foo4587 = Foo4587.Foo Foo4586.foo

    let tryGetFoo (foo: Foo4587) : Foo4586 option =
        match foo with
        | Foo4587.Foo foo -> Some foo
        | Foo4587.Bar -> None
