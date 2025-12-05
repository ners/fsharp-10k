namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8652 =
    | Foo of Foo8651
    | Bar

[<RequireQualifiedAccess>]
module Foo8652 =
    let foo: Foo8652 = Foo8652.Foo Foo8651.foo

    let tryGetFoo (foo: Foo8652) : Foo8651 option =
        match foo with
        | Foo8652.Foo foo -> Some foo
        | Foo8652.Bar -> None
