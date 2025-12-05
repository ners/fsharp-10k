namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8916 =
    | Foo of Foo8915
    | Bar

[<RequireQualifiedAccess>]
module Foo8916 =
    let foo: Foo8916 = Foo8916.Foo Foo8915.foo

    let tryGetFoo (foo: Foo8916) : Foo8915 option =
        match foo with
        | Foo8916.Foo foo -> Some foo
        | Foo8916.Bar -> None
