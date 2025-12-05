namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8245 =
    | Foo of Foo8244
    | Bar

[<RequireQualifiedAccess>]
module Foo8245 =
    let foo: Foo8245 = Foo8245.Foo Foo8244.foo

    let tryGetFoo (foo: Foo8245) : Foo8244 option =
        match foo with
        | Foo8245.Foo foo -> Some foo
        | Foo8245.Bar -> None
