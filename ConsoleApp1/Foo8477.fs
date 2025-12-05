namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8477 =
    | Foo of Foo8476
    | Bar

[<RequireQualifiedAccess>]
module Foo8477 =
    let foo: Foo8477 = Foo8477.Foo Foo8476.foo

    let tryGetFoo (foo: Foo8477) : Foo8476 option =
        match foo with
        | Foo8477.Foo foo -> Some foo
        | Foo8477.Bar -> None
