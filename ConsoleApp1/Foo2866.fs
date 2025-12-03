namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2866 = Foo of Foo2865 | Bar

[<RequireQualifiedAccess>]
module Foo2866 =
    let foo: Foo2866 = Foo2866.Foo Foo2865.foo
