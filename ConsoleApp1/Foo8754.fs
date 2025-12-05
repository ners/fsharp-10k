namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8754 =
    | Foo of Foo8753
    | Bar

[<RequireQualifiedAccess>]
module Foo8754 =
    let foo: Foo8754 = Foo8754.Foo Foo8753.foo

    let tryGetFoo (foo: Foo8754) : Foo8753 option =
        match foo with
        | Foo8754.Foo foo -> Some foo
        | Foo8754.Bar -> None
