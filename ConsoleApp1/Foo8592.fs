namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8592 =
    | Foo of Foo8591
    | Bar

[<RequireQualifiedAccess>]
module Foo8592 =
    let foo: Foo8592 = Foo8592.Foo Foo8591.foo

    let tryGetFoo (foo: Foo8592) : Foo8591 option =
        match foo with
        | Foo8592.Foo foo -> Some foo
        | Foo8592.Bar -> None
