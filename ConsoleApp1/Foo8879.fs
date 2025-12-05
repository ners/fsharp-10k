namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8879 =
    | Foo of Foo8878
    | Bar

[<RequireQualifiedAccess>]
module Foo8879 =
    let foo: Foo8879 = Foo8879.Foo Foo8878.foo

    let tryGetFoo (foo: Foo8879) : Foo8878 option =
        match foo with
        | Foo8879.Foo foo -> Some foo
        | Foo8879.Bar -> None
