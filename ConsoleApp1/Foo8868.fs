namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8868 =
    | Foo of Foo8867
    | Bar

[<RequireQualifiedAccess>]
module Foo8868 =
    let foo: Foo8868 = Foo8868.Foo Foo8867.foo

    let tryGetFoo (foo: Foo8868) : Foo8867 option =
        match foo with
        | Foo8868.Foo foo -> Some foo
        | Foo8868.Bar -> None
