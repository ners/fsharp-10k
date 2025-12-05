namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo157 =
    | Foo of Foo156
    | Bar

[<RequireQualifiedAccess>]
module Foo157 =
    let foo: Foo157 = Foo157.Foo Foo156.foo

    let tryGetFoo (foo: Foo157) : Foo156 option =
        match foo with
        | Foo157.Foo foo -> Some foo
        | Foo157.Bar -> None
