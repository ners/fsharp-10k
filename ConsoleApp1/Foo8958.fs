namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8958 =
    | Foo of Foo8957
    | Bar

[<RequireQualifiedAccess>]
module Foo8958 =
    let foo: Foo8958 = Foo8958.Foo Foo8957.foo

    let tryGetFoo (foo: Foo8958) : Foo8957 option =
        match foo with
        | Foo8958.Foo foo -> Some foo
        | Foo8958.Bar -> None
