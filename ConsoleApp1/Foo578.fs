namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo578 =
    | Foo of Foo577
    | Bar

[<RequireQualifiedAccess>]
module Foo578 =
    let foo: Foo578 = Foo578.Foo Foo577.foo

    let tryGetFoo (foo: Foo578) : Foo577 option =
        match foo with
        | Foo578.Foo foo -> Some foo
        | Foo578.Bar -> None
