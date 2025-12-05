namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8892 =
    | Foo of Foo8891
    | Bar

[<RequireQualifiedAccess>]
module Foo8892 =
    let foo: Foo8892 = Foo8892.Foo Foo8891.foo

    let tryGetFoo (foo: Foo8892) : Foo8891 option =
        match foo with
        | Foo8892.Foo foo -> Some foo
        | Foo8892.Bar -> None
