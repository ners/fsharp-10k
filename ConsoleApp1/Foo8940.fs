namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8940 =
    | Foo of Foo8939
    | Bar

[<RequireQualifiedAccess>]
module Foo8940 =
    let foo: Foo8940 = Foo8940.Foo Foo8939.foo

    let tryGetFoo (foo: Foo8940) : Foo8939 option =
        match foo with
        | Foo8940.Foo foo -> Some foo
        | Foo8940.Bar -> None
