namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8755 =
    | Foo of Foo8754
    | Bar

[<RequireQualifiedAccess>]
module Foo8755 =
    let foo: Foo8755 = Foo8755.Foo Foo8754.foo

    let tryGetFoo (foo: Foo8755) : Foo8754 option =
        match foo with
        | Foo8755.Foo foo -> Some foo
        | Foo8755.Bar -> None
