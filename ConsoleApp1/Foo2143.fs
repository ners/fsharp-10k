namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2143 =
    | Foo of Foo2142
    | Bar

[<RequireQualifiedAccess>]
module Foo2143 =
    let foo: Foo2143 = Foo2143.Foo Foo2142.foo

    let tryGetFoo (foo: Foo2143) : Foo2142 option =
        match foo with
        | Foo2143.Foo foo -> Some foo
        | Foo2143.Bar -> None
