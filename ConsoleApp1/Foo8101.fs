namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8101 = Foo of Foo8100 | Bar

[<RequireQualifiedAccess>]
module Foo8101 =
    let foo: Foo8101 = Foo8101.Foo Foo8100.foo
