namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8799 = Foo of Foo8798 | Bar

[<RequireQualifiedAccess>]
module Foo8799 =
    let foo: Foo8799 = Foo8799.Foo Foo8798.foo
