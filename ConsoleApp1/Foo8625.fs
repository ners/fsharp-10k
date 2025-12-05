namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8625 =
    | Foo of Foo8624
    | Bar

[<RequireQualifiedAccess>]
module Foo8625 =
    let foo: Foo8625 = Foo8625.Foo Foo8624.foo

    let tryGetFoo (foo: Foo8625) : Foo8624 option =
        match foo with
        | Foo8625.Foo foo -> Some foo
        | Foo8625.Bar -> None
