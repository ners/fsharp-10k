namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8736 =
    | Foo of Foo8735
    | Bar

[<RequireQualifiedAccess>]
module Foo8736 =
    let foo: Foo8736 = Foo8736.Foo Foo8735.foo

    let tryGetFoo (foo: Foo8736) : Foo8735 option =
        match foo with
        | Foo8736.Foo foo -> Some foo
        | Foo8736.Bar -> None
