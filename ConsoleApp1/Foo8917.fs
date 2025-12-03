namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8917 = Foo of Foo8916 | Bar

[<RequireQualifiedAccess>]
module Foo8917 =
    let foo: Foo8917 = Foo8917.Foo Foo8916.foo
