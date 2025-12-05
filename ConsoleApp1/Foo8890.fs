namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8890 =
    | Foo of Foo8889
    | Bar

[<RequireQualifiedAccess>]
module Foo8890 =
    let foo: Foo8890 = Foo8890.Foo Foo8889.foo

    let tryGetFoo (foo: Foo8890) : Foo8889 option =
        match foo with
        | Foo8890.Foo foo -> Some foo
        | Foo8890.Bar -> None
