namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo407 =
    | Foo of Foo406
    | Bar

[<RequireQualifiedAccess>]
module Foo407 =
    let foo: Foo407 = Foo407.Foo Foo406.foo

    let tryGetFoo (foo: Foo407) : Foo406 option =
        match foo with
        | Foo407.Foo foo -> Some foo
        | Foo407.Bar -> None
