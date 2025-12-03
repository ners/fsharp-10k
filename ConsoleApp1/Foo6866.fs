namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6866 = Foo of Foo6865 | Bar

[<RequireQualifiedAccess>]
module Foo6866 =
    let foo: Foo6866 = Foo6866.Foo Foo6865.foo
