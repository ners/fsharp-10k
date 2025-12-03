namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8545 = Foo of Foo8544 | Bar

[<RequireQualifiedAccess>]
module Foo8545 =
    let foo: Foo8545 = Foo8545.Foo Foo8544.foo
