namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8804 =
    | Foo of Foo8803
    | Bar

[<RequireQualifiedAccess>]
module Foo8804 =
    let foo: Foo8804 = Foo8804.Foo Foo8803.foo

    let tryGetFoo (foo: Foo8804) : Foo8803 option =
        match foo with
        | Foo8804.Foo foo -> Some foo
        | Foo8804.Bar -> None
