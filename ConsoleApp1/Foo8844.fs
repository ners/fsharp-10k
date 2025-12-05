namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8844 =
    | Foo of Foo8843
    | Bar

[<RequireQualifiedAccess>]
module Foo8844 =
    let foo: Foo8844 = Foo8844.Foo Foo8843.foo

    let tryGetFoo (foo: Foo8844) : Foo8843 option =
        match foo with
        | Foo8844.Foo foo -> Some foo
        | Foo8844.Bar -> None
