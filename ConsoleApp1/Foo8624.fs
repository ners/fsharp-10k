namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8624 =
    | Foo of Foo8623
    | Bar

[<RequireQualifiedAccess>]
module Foo8624 =
    let foo: Foo8624 = Foo8624.Foo Foo8623.foo

    let tryGetFoo (foo: Foo8624) : Foo8623 option =
        match foo with
        | Foo8624.Foo foo -> Some foo
        | Foo8624.Bar -> None
