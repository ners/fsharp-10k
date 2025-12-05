namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8887 =
    | Foo of Foo8886
    | Bar

[<RequireQualifiedAccess>]
module Foo8887 =
    let foo: Foo8887 = Foo8887.Foo Foo8886.foo

    let tryGetFoo (foo: Foo8887) : Foo8886 option =
        match foo with
        | Foo8887.Foo foo -> Some foo
        | Foo8887.Bar -> None
