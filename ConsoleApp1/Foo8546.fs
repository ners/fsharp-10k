namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8546 = Foo of Foo8545 | Bar

[<RequireQualifiedAccess>]
module Foo8546 =
    let foo: Foo8546 = Foo8546.Foo Foo8545.foo
